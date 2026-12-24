/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Resolume FF_EFFECT video filter shader applying RGB split, kaleidoscopic mirror folding, and audio-reactive zoom.",
  "CREDIT": "Expert VJ Shader Programmer",
  "CATEGORIES": ["Effect", "Filter", "Glitch"],
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uKaleidoSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uRgbSplit", "TYPE": "float", "DEFAULT": 0.01, "MIN": 0.0, "MAX": 0.05 },
    { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float bass = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
    
    // Kaleidoscopic mirror transformation
    float r = length(p);
    float theta = atan(p.y, p.x);
    float segmentAngle = 6.2831853 / uKaleidoSegments;
    theta = mod(theta, segmentAngle);
    theta = abs(theta - segmentAngle * 0.5);
    
    vec2 uvK = vec2(cos(theta), sin(theta)) * r * (1.0 - bass * 0.2) + 0.5;
    uvK = clamp(uvK, 0.0, 1.0);
    
    // RGB Chromatic Aberration Split
    float split = uRgbSplit + bass * 0.02;
    vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(uvK + vec2(split, 0.0), 0.0, 1.0));
    vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(uvK, 0.0, 1.0));
    vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(uvK - vec2(split, 0.0), 0.0, 1.0));
    
    vec4 finalCol = vec4(colR.r, colG.g, colB.b, 1.0);
    gl_FragColor = finalCol;
}
