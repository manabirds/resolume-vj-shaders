/*{
  "DESCRIPTION": "Op-Art kinetic moire interference pattern with hypnotic Lissajous modulation for Layer 3 overlays.",
  "CREDIT": "VJ Shader",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "density", "TYPE": "float", "DEFAULT": 15.0, "MIN": 3.0, "MAX": 50.0 },
    { "NAME": "moireRotation", "TYPE": "float", "DEFAULT": 0.5, "MIN": -2.0, "MAX": 2.0 },
    { "NAME": "lissajousRatio", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "sharpness", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "pulseIntensity", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

mat2 rotate2D(float angle) {
    float s = sin(angle);
    float c = cos(angle);
    return mat2(c, -s, s, c);
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;

    float pulse = 1.0 + sin(t * 3.0) * pulseIntensity * 0.3;
    st *= pulse;

    vec2 offset1 = vec2(sin(t * 0.7) * 0.25, cos(t * 0.7 * lissajousRatio) * 0.25);
    vec2 pos1 = st - offset1;
    float dist1 = length(pos1);
    float angle1 = atan(pos1.y, pos1.x);

    vec2 offset2 = vec2(cos(t * 0.9 * lissajousRatio) * 0.25, sin(t * 0.9) * 0.25);
    vec2 pos2 = rotate2D(t * moireRotation) * (st - offset2);
    float dist2 = length(pos2);
    float angle2 = atan(pos2.y, pos2.x);

    float wave1 = sin((dist1 * density) + angle1 * 2.0 - t * 2.0);
    float wave2 = sin((dist2 * density) - angle2 * 3.0 + t * 2.5);
    float interference = (wave1 + wave2) * 0.5;

    float threshold = mix(0.1, 0.95, sharpness);
    float pattern = smoothstep(1.0 - threshold, 1.0, abs(interference));

    float centerDistance = length(st);
    float edgeMask = smoothstep(0.95, 0.45, centerDistance);
    float finalPattern = pattern * edgeMask;

    float colorHue = fract(hueShift + dist1 * 0.2 + t * 0.05);
    vec3 color = hsv2rgb(vec3(colorHue, 0.8, finalPattern));
    float luma = dot(color, vec3(0.299, 0.587, 0.114));

    gl_FragColor = vec4(color, luma);
}