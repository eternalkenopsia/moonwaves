using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
class Render {
 static void Main(){
 int w=116,h=32;
 var c=new char[w*h]; var b=new byte[w*h];
 var colors=Array.ConvertAll(Moonwaves.Colors(0),s=>new SolidBrush(ColorTranslator.FromHtml("#"+s)));
 var font=new Font("Consolas",14,FontStyle.Bold,GraphicsUnit.Pixel);
 var img=new Bitmap(w*8,h*16);
 var g=Graphics.FromImage(img);
 var indexed=new Bitmap(w*8,h*16,PixelFormat.Format8bppIndexed);
 var pal=indexed.Palette;
 var lookup=new byte[256];
 for(byte j=0;j<colors.Length;j++){pal.Entries[j]=colors[j].Color;lookup[colors[j].Color.G]=j;}
 indexed.Palette=pal;
 var rect=new Rectangle(0,0,img.Width,img.Height);
 var pixels=new byte[img.Width*img.Height*4];var ids=new byte[pixels.Length/4];
 g.TextRenderingHint=TextRenderingHint.SingleBitPerPixelGridFit;
 using(var file=new BinaryWriter(File.Create("moonwaves.gif"))){
 for(int n=0;n<80;n++){
 Moonwaves.Draw(c,b,w,h,n*.08,1,true);
 g.Clear(colors[0].Color);
 for(int i=0;i<c.Length;i++) if(c[i]!=' ')g.DrawString(c[i].ToString(),font,colors[b[i]],i%w*8-2,i/w*16-1);
 if(n==0)img.Save("check.png",ImageFormat.Png);
 var m=new MemoryStream(); var src=img.LockBits(rect,ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
 System.Runtime.InteropServices.Marshal.Copy(src.Scan0,pixels,0,pixels.Length);img.UnlockBits(src);
 for(int j=0;j<ids.Length;j++)ids[j]=lookup[pixels[4*j+1]];
 var dst=indexed.LockBits(rect,ImageLockMode.WriteOnly,PixelFormat.Format8bppIndexed);
 System.Runtime.InteropServices.Marshal.Copy(ids,0,dst.Scan0,ids.Length);indexed.UnlockBits(dst);
 indexed.Save(m,ImageFormat.Gif); var data=m.ToArray();
 int size=6<<(data[10]&7),p=13+size;
 if(n==0){
 file.Write(System.Text.Encoding.ASCII.GetBytes("GIF89a")); file.Write(data,6,p-6);
 file.Write(new byte[]{33,255,11});file.Write(System.Text.Encoding.ASCII.GetBytes("NETSCAPE2.0"));file.Write(new byte[]{3,1,0,0,0});}
 while(data[p]==33){p+=2;while(data[p]!=0)p+=1+data[p];p++;}
 if(data[p]!=44)throw new Exception();
 file.Write(new byte[]{33,249,4,4,8,0,0,0});
 file.Write(data,p,9);file.Write((byte)(128|(data[10]&7)));file.Write(data,13,size);
 file.Write(data,p+10,data.Length-p-11);
 }file.Write((byte)59);}
 }}
