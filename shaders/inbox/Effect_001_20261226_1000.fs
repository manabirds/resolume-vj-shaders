/*{ "ISFVSN": "2.0", "TYPE": "IMAGE", "DESCRIPTION": "Resolume video filter processing live input frames with bold club VJ effects including RGB chromatic aberration splits and dynamic kaleidoscopic symmetry.", "INPUTS": [ { "NAME": "inputImage", "TYPE": "image" }, { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uSplitAmount", "TYPE": "float", "DEFAULT": 0.01, "MIN": 0.0, "MAX": 0.05 } ] }*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 centerUV = uv - 0.5;
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float r = length(centerUV);
    float theta = atan(centerUV.y, centerUV.x) + t * 0.2;
    vec2 foldUV = 0.5 + r * vec2(cos(theta), sin(theta));
    vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(foldUV + vec2(uSplitAmount, 0.0), 0.0, 1.0));
    vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(foldUV, 0.0, 1.0));
    vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(foldUV - vec2(uSplitAmount, 0.0), 0.0, 1.0));
    vec4 finalCol = vec4(colR.r, colG.g, colB.b, 1.0);
    gl_FragColor = finalCol;
}
