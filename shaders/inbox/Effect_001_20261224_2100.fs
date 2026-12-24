/*{ "ISFVSN": "2.0", "DESCRIPTION": "Resolume FF_EFFECT video filter shader with chromatic aberration and kaleidoscope", "INPUTS": [ { "NAME": "inputImage", "TYPE": "image" }, { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "splitAmount", "TYPE": "float", "DEFAULT": 0.005, "MIN": 0.0, "MAX": 0.05 }, { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 } ] }*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 center = uv - 0.5;
    float r = length(center);
    float theta = atan(center.y, center.x);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    theta = mod(theta, 0.785398) - 0.392699;
    vec2 uvKaleido = 0.5 + vec2(cos(theta), sin(theta)) * r * zoom;
    vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(uvKaleido + vec2(splitAmount, 0.0), 0.0, 1.0));
    vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(uvKaleido, 0.0, 1.0));
    vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(uvKaleido - vec2(splitAmount, 0.0), 0.0, 1.0));
    gl_FragColor = vec4(colR.r, colG.g, colB.b, 1.0);
}
