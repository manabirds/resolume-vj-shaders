/*{ "ISFVSN": "2.0", "TYPE": "FF_EFFECT", "DESCRIPTION": "Resolume FF_EFFECT video filter applying RGB chromatic aberration split and kaleidoscope mirror folding.", "INPUTS": [ { "NAME": "inputImage", "TYPE": "image" }, { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uSplit", "TYPE": "float", "DEFAULT": 0.01, "MIN": 0.0, "MAX": 0.05 }, { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 centerUV = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(centerUV);
    float theta = atan(centerUV.y, centerUV.x);
    float segs = max(uSegments, 2.0);
    theta = mod(theta, 6.2831853 / segs);
    centerUV = vec2(cos(theta), sin(theta)) * r;
    vec2 baseUV = 0.5 + centerUV;
    float audioBass = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
    float splitAmt = uSplit * (1.0 + audioBass * 2.0);
    vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(baseUV + vec2(splitAmt, 0.0), 0.0, 1.0));
    vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(baseUV, 0.0, 1.0));
    vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(baseUV - vec2(splitAmt, 0.0), 0.0, 1.0));
    vec4 col = vec4(colR.r, colG.g, colB.b, 1.0);
    gl_FragColor = col;
}
