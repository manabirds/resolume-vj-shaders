/*{ "ISFVSN": "2.0", "DESCRIPTION": "Live input imagery fractures through crisp angular kaleidoscope folds while beat-driven RGB prism splits and horizontal scanline glitches slice dynamically across the frame.", "INPUTS": [ { "NAME": "inputImage", "TYPE": "image" }, { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uPrismSplit", "TYPE": "float", "DEFAULT": 0.01, "MIN": 0.0, "MAX": 0.05 }, { "NAME": "uGlitch", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ]}*/
precision mediump float;
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 centerUV = uv - 0.5;
    centerUV.x *= RENDERSIZE.x / RENDERSIZE.y;
    float r = length(centerUV);
    float a = atan(centerUV.y, centerUV.x);
    float segAngle = 6.2831853 / uSegments;
    a = mod(a, segAngle);
    a = abs(a - segAngle * 0.5);
    vec2 foldedUV = vec2(cos(a), sin(a)) * r + 0.5;
    float audio = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    vec2 rOffset = vec2(uPrismSplit + audio * 0.02, 0.0);
    vec2 gOffset = vec2(0.0);
    vec2 bOffset = vec2(-uPrismSplit - audio * 0.02, 0.0);
    float rCol = IMG_NORM_PIXEL(inputImage, clamp(foldedUV + rOffset, 0.0, 1.0)).r;
    float gCol = IMG_NORM_PIXEL(inputImage, clamp(foldedUV + gOffset, 0.0, 1.0)).g;
    float bCol = IMG_NORM_PIXEL(inputImage, clamp(foldedUV + bOffset, 0.0, 1.0)).b;
    vec3 col = vec3(rCol, gCol, bCol);
    float scan = sin(uv.y * RENDERSIZE.y * 0.5 + TIME * uSpeed * 10.0);
    col += scan * uGlitch * 0.1;
    gl_FragColor = vec4(col, 1.0);
}
