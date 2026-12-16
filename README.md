SHADERS
--------------------------------
1) Reflection Shader

I used the reflection shader to make the ice itself look like actual ice that reflects, but still has its own visible texture. I got a skybox asset and an ice rink texture from online to use for this shader. This shader works by taking the camera's view direction and using that to get normal, and then using that and the cubemap, it can calculate the reflection from the direction the camera is viewing. It then takes the cubemap reflection, and blends it with the ice texture to make it look like the ice itself is reflecting. It was done this way so the ice looks like it's reflecting like it would in real life.

<img width="310" height="311" alt="image" src="https://github.com/user-attachments/assets/74375074-ac5b-4fbf-b542-f24dd031ad81" />

2) Glass Shader

I used the glass shader to make the glass barrier between the stands and the rink, so it is see through. I used a minecraft glass texture from online in order to give it an outline and a bit of shine.  This shader works by using the texture's transparent alpha at the end while maintaining the color and lighting. This shader uses diffuse lighting. The shader was done this way to keep the glass transparent, but still have the ability to add a texture to it so that there could be a frame.

<img width="541" height="271" alt="image" src="https://github.com/user-attachments/assets/624bd5f3-8d31-4d94-b841-c0207b83bae2" />

3) Multiple UV Swapping Shader

I used the multiple UV swapping shader to make the crowd look like its cheering the hockey players on. I got an image of a crowd from online. This shader works by getting a sine wave that is constantly moving using time multiplied by a variable, a comparison looks at the sine wave and swaps between UV1 and UV0 whenever the sine wave is negative or positive. This causes the uvs to be able to swap back and forth at whatever speed is chosen. I used this shader to make the crowd feel more alive.

<img width="698" height="281" alt="image" src="https://github.com/user-attachments/assets/f4a6b407-a960-41b6-b05d-672c4a3ca989" />

<img width="471" height="278" alt="image" src="https://github.com/user-attachments/assets/17aad451-6535-4a70-9528-cc3caebec7f5" />

4) Scrolling Shader.

I used a scrolling shader to make the goalie look like they are going back and forth guarding the net. This shader works by using a sine wave to move the offset of the goalie image back and forth. I used this so that it looks like the goalie is actively trying to stop you from scoring.

<img width="626" height="296" alt="image" src="https://github.com/user-attachments/assets/8a0033d0-6b5d-4679-91d9-db5bf5870470" />

<img width="488" height="293" alt="image" src="https://github.com/user-attachments/assets/5a361b9c-6bbe-40f6-9b13-90278e8d7057" />

DIAGRAM
-----------------

<img width="825" height="233" alt="image" src="https://github.com/user-attachments/assets/a7b54cce-3ea3-467a-8d25-43cd7af5c3af" />


REFERENCES:
-----------------------
https://pngimg.com/image/26495
https://a4.espncdn.com/combiner/i?img=%2Fphoto%2F2021%2F1004%2Fr918342_1296x729_16%2D9.jpg
https://media.forgecdn.net/avatars/thumbnails/1121/562/256/256/638677037000416176.png
https://as2.ftcdn.net/jpg/01/66/51/01/1000_F_166510116_niSYDhZej06t5nlHEjqInfjPFt6ijRzN.jpg
