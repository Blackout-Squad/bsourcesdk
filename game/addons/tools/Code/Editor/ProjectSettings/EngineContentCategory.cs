namespace Editor.ProjectSettingPages;

[Title( "Engine Content" ), Icon( "inventory_2" )]
internal sealed class EngineContentCategory : ProjectSettingsWindow.Category
{
	[Title( "Load Built-in Content" )]
	public bool LoadBuiltInContent { get; set; }

	[Title( "Load Mounts" )]
	public bool LoadMounts { get; set; }

	public override void OnInit( Project project )
	{
		LoadBuiltInContent = project.Config.LoadBuiltInContent;
		LoadMounts = project.Config.LoadMounts;

		var so = this.GetSerialized();
		var sheet = new ControlSheet();
		sheet.AddRow( so.GetProperty( nameof( LoadBuiltInContent ) ) );
		sheet.AddRow( so.GetProperty( nameof( LoadMounts ) ) );

		BodyLayout.Add( sheet );
		BodyLayout.Add( new InformationBox( "Both are off by default, so the editor doesn't scan thousands of assets the project doesn't use when it starts. " +
			"Changes apply the next time the project is opened." ) );
		BodyLayout.AddStretchCell();

		ListenForChanges( so );
	}

	public override void OnSave()
	{
		Project.Config.LoadBuiltInContent = LoadBuiltInContent;
		Project.Config.LoadMounts = LoadMounts;

		base.OnSave();
	}
}
