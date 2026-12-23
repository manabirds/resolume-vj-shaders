/*{ "ISFVSN": "2.0", "TYPE": "FF_EFFECT", "DESCRIPTION": "RGB Chromatic Aberration & Kaleidoscopic Glitch Filter", "INPUTS": [ { "NAME": "inputImage", "TYPE": "image" }, { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uAmount", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.1 }, { "NAME": "uZoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 centerUV = uv - 0.5;
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    
    float audioBoost = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
    float currentZoom = uZoom + audioBoost * 0.1;
    
    centerUV *= currentZoom;
    vec2 scaledUV = centerUV + 0.5;
    
    float amt = uAmount * (1.0 + audioBoost);
    vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(scaledUV + vec2(amt, 0.0), 0.0, 1.0));
    vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(scaledUV, 0.0, 1.0));
    vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(scaledUV - vec2(amt, 0.0), 0.0, 1.0));
    
    gl_FragColor = vec4(colR.r, colG.g, colB.b, 1.0);
}
