/*{
  "DESCRIPTION": "Hypnotic Op-Art Moire interference background generator for Layer 2.",
  "CREDIT": "VJ Shader",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "density", "TYPE": "float", "DEFAULT": 18.0, "MIN": 5.0, "MAX": 50.0 },
    { "NAME": "warp", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "rotation", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.14159 },
    { "NAME": "moireScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "contrast", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }
  ]
}*/

vec3 palette(in float t, in vec3 a, in vec3 b, in vec3 c, in vec3 d) {
    return a + b * cos(6.28318 * (c * t + d));
}

mat2 rotate2D(float angle) {
    float s = sin(angle);
    float c = cos(angle);
    return mat2(c, -s, s, c);
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;

    vec2 uv = st;
    uv.x += sin(uv.y * 4.0 + t) * warp * 0.15;
    uv.y += cos(uv.x * 4.0 + t * 0.8) * warp * 0.15;

    vec2 uv1 = rotate2D(t * 0.1 + rotation) * uv;
    float stripe1 = sin(uv1.x * density + t);

    vec2 uv2 = rotate2D(-t * 0.15 - rotation * 0.5) * (uv * moireScale);
    float stripe2 = cos(uv2.y * density * 0.9 - t * 1.2);

    float lissajous = sin(uv.x * density * 0.5 + sin(t + uv.y * 3.0) * 3.0);

    float pattern = stripe1 * stripe2 + lissajous * 0.5;
    pattern = sin(pattern * 3.14159);
    pattern = pow(abs(pattern), contrast);

    float d = length(st);
    vec3 col = palette(
        pattern * 0.3 + d * 0.4 + hueShift + t * 0.05,
        vec3(0.5, 0.5, 0.5),
        vec3(0.5, 0.5, 0.5),
        vec3(1.0, 1.0, 1.0),
        vec3(0.00, 0.33, 0.67)
    );

    float vignette = smoothstep(1.2, 0.2, d);
    col *= mix(0.7, 1.0, vignette);

    gl_FragColor = vec4(col, 1.0);
}