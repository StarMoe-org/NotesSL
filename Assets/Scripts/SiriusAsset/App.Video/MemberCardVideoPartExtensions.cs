namespace App.Video
{
	public static class MemberCardVideoPartExtensions
	{
		public static string ToFileName(this MemberCardVideoPart part)
		{
			return ((uint)part >= 4u) ? string.Empty : (part switch
			{
				MemberCardVideoPart.AnimePart1 => "anime_part1", 
				MemberCardVideoPart.AnimePart2 => "anime_part2", 
				MemberCardVideoPart.Live2DIn => "live2d_in", 
				_ => "live2d_loop", 
			});
		}
	}
}
