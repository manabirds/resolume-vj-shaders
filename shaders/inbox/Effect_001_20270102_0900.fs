/*{ "ISFVSN": "2.0", "DESCRIPTION": "Live input video fractures into mirrored octagonal prism sectors sliced by horizontal displacement tears and crisp radial chromatic aberration pulses synced to incoming transients.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 1.0, "MAX": 5.0 }, { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "inputImage", "TYPE": "image" } ] }*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 centerUV = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed * 0.5, 8.0);
    float audioTrig = pow(clamp(audioBass, 0.0, 1.0), 2.5);
    float r = length(centerUV);
    float a = atan(centerUV.y, centerUV.x);
    float sectors = 8.0;
    a = mod(a, 6.2831853 / sectors);
    a = abs(a - 3.14159265 / sectors);
    vec2 p = vec2(cos(a), sin(a)) * r * scale;
    p.x += step(0.7, fract(t + p.y * 4.0)) * glitchAmount * (audioTrig + 0.2) * (fract(sin(TIME) * 43.0) - 0.5);
    float split = 0.01 * (glitchAmount + audioTrig);
    vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(uv + vec2(split, 0.0), 0.0, 1.0));
    vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(uv, 0.0, 1.0));
    vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(uv - vec2(split, 0.0), 0.0, 1.0));
    vec3 col = vec3(colR.r, colG.g, colB.b);
    col += vec3(0.1, 0.2, 0.3) * smoothstep(0.4, 0.0, r);
    gl_FragColor = vec4(col, 1.0);
}
