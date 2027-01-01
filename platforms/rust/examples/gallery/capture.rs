// SPDX-License-Identifier: Apache-2.0
use super::*;
use iced::{Renderer, mouse};
use iced_runtime::{
    UserInterface,
    core::renderer::{self, Headless},
    user_interface::Cache,
};
use std::{fs::File, io::BufWriter, path::Path};

// Render the current widget tree directly. Window screenshots may still
// contain the previous page if a compositor throttles a covered window.
pub(super) fn renderer() -> Renderer {
    tokio::runtime::Builder::new_current_thread()
        .enable_all()
        .build()
        .unwrap()
        .block_on(<Renderer as Headless>::new(
            iced::Font::DEFAULT,
            16.into(),
            Some("tiny-skia"),
        ))
        .expect("tiny-skia renderer")
}

pub(super) fn generate(dir: &Path, width: f32, dark: bool) -> std::io::Result<()> {
    let mut renderer = renderer();
    let (mut app, _) = init(width, dark);
    app.backend = format!("Iced 0.14  ·  {}", renderer.name());
    let size = Size::new(width, 800.);
    let physical = Size::new((size.width * 1.5) as u32, 1200);
    for (id, (name, _)) in PAGES.iter().enumerate() {
        app.page = Transition::new(id);
        app.overlay = if id == 8 {
            Overlay::Dialog
        } else {
            Overlay::None
        };
        let mut tree = UserInterface::build(app.view(), size, Cache::new(), &mut renderer);
        let _ = tree.update(
            &[iced::Event::Window(window::Event::RedrawRequested(
                Instant::now(),
            ))],
            mouse::Cursor::Unavailable,
            &mut renderer,
            &mut iced_runtime::core::clipboard::Null,
            &mut Vec::new(),
        );
        tree.draw(
            &mut renderer,
            &app.ui.theme(),
            &renderer::Style {
                text_color: app.ui.color(Role::Text),
            },
            mouse::Cursor::Unavailable,
        );
        let pixels = renderer.screenshot(physical, 1.5, app.ui.color(Role::Bg));
        let name = format!("{name}-{}", if dark { "dark" } else { "light" });
        write(dir, &name, &window::Screenshot::new(pixels, physical, 1.5))?;
    }
    Ok(())
}

pub fn write(root: &Path, name: &str, shot: &window::Screenshot) -> std::io::Result<()> {
    std::fs::create_dir_all(root)?;
    let file = File::create(root.join(format!("rust-{name}.png")))?;
    let mut encoder = png::Encoder::new(BufWriter::new(file), shot.size.width, shot.size.height);
    encoder.set_compression(png::Compression::Fast);
    encoder.set_color(png::ColorType::Rgba);
    encoder.set_depth(png::BitDepth::Eight);
    let mut writer = encoder.write_header()?;
    writer.write_image_data(&shot.rgba)?;
    writer.finish()?;
    println!(
        "{} × {} @ {}   {name}",
        shot.size.width, shot.size.height, shot.scale_factor
    );
    Ok(())
}
