/*{
"ISFVSN": "2.0",
"DESCRIPTION": "Resolume FF_EFFECT input video filter with chromatic aberration and kaleidoscope.",
"TYPE": "IMAGE",
"INPUTS": [
{"NAME": "inputImage", "TYPE": "image"},
{"NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0},
{"NAME": "uSplit", "TYPE": "float", "DEFAULT": 0.01, "MIN": 0.0, "MAX": 0.05}
]
}*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 centered = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float r = length(centered);
    float a = atan(centered.y, centered.x);
    a = mod(a, 1.57079) - 0.785398;
    vec2 uvKaleido = vec2(cos(a), sin(a)) * r + 0.5;
    
    vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(uvKaleido + vec2(uSplit, 0.0), 0.0, 1.0));
    vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(uvKaleido, 0.0, 1.0));
    vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(uvKaleido - vec2(uSplit, 0.0), 0.0, 1.0));
    
    vec4 finalCol = vec4(colR.r, colG.g, colB.b, 1.0);
    gl_FragColor = finalCol;
}
