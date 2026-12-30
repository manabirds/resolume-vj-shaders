/*{ "ISFVSN": "2.0", "DESCRIPTION": "Live video input undergoes bold club VJ processing featuring RGB chromatic aberration splits and dynamic kaleidoscopic symmetry folds.", "INPUTS": [ { "NAME": "inputImage", "TYPE": "image" }, { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 }, { "NAME": "uSplit", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.0, "MAX": 0.1 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 center = uv - 0.5;
    float r = length(center);
    float theta = atan(center.y, center.x);
    float seg = 6.2831853 / uSegments;
    theta = mod(theta, seg);
    theta = abs(theta - seg * 0.5);
    vec2 kaleidoUV = vec2(cos(theta), sin(theta)) * r + 0.5;
    float audioPunch = pow(clamp(uAudioBass, 0.0, 1.0), 2.0);
    vec2 zoomUV = 0.5 + (kaleidoUV - 0.5) * (1.0 - audioPunch * 0.15);
    float splitAmt = uSplit * (1.0 + audioPunch * 2.0);
    vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(zoomUV + vec2(splitAmt, 0.0), 0.0, 1.0));
    vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(zoomUV, 0.0, 1.0));
    vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(zoomUV - vec2(splitAmt, 0.0), 0.0, 1.0));
    vec3 col = vec3(colR.r, colG.g, colB.b);
    gl_FragColor = vec4(col, 1.0);
}
