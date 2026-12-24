/*{ "ISFVSN": "2.0", "TYPE": "IMAGE", "DESCRIPTION": "Resolume FF_EFFECT video filter shader processing live input video with glitch and kaleidoscope.", "INPUTS": [ { "NAME": "inputImage", "TYPE": "image" }, { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uZoom", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uSplit", "TYPE": "float", "DEFAULT": 0.005, "MIN": 0.0, "MAX": 0.03 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 centerUV = uv - 0.5;
    
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float bass = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
    
    float r = length(centerUV);
    float theta = atan(centerUV.y, centerUV.x);
    theta = mod(theta, 1.570796) - 0.785398;
    
    vec2 kalUV = vec2(cos(theta), sin(theta)) * r * (uZoom + bass * 0.2) + 0.5;
    
    vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(kalUV + vec2(uSplit, 0.0), 0.0, 1.0));
    vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(kalUV, 0.0, 1.0));
    vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(kalUV - vec2(uSplit, 0.0), 0.0, 1.0));
    
    vec4 finalCol = vec4(colR.r, colG.g, colB.b, 1.0);
    finalCol.rgb += bass * 0.15;
    
    gl_FragColor = finalCol;
}
