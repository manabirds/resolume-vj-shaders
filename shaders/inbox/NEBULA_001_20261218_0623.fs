/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Deep Space Nebula and Stardust",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash21(vec2 p) { return fract(sin(dot(p, vec2(27.619, 57.383))) * 43758.5453); }
float vNoise(vec2 p) {
    vec2 i = floor(p); vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x), mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}

float fbm(vec2 p, vec2 loopOffset) {
    float val = 0.0; float amp = 0.5;
    mat2 rot = mat2(0.8, -0.6, 0.6, 0.8);
    for (int i = 0; i < 5; i++) {
        val += amp * vNoise(p + loopOffset);
        p = rot * p * 2.02;
        amp *= 0.5;
    }
    return val;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    vec2 loopMotion = vec2(cos(t), sin(t)) * 0.4;
    float audio = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);

    vec2 p = uv * uScale;
    float gas = fbm(p, loopMotion) * uDensity;
    float ridge = pow(1.0 - abs(fbm(p * 1.5 + 1.2, -loopMotion) * 2.0 - 1.0), 3.0);

    vec2 starGrid = fract(uv * 35.0) - 0.5;
    float starH = hash21(floor(uv * 35.0));
    float stars = smoothstep(0.04, 0.0, length(starGrid)) * step(0.92, starH) * uStarfield;

    vec3 cIndigo = vec3(0.05, 0.05, 0.25);
    vec3 cViolet = vec3(0.5, 0.1, 0.6);
    vec3 cCyan = vec3(0.1, 0.8, 0.9);
    vec3 cGold = vec3(1.0, 0.8, 0.3);

    vec3 col = mix(cIndigo, cViolet, clamp(gas, 0.0, 1.0));
    col = mix(col, cCyan, clamp(ridge * 1.2, 0.0, 1.0));
    col += cGold * (ridge * gas) * (1.0 + audio * 1.8);
    col += vec3(stars) * (0.8 + 0.4 * sin(t * 3.0 + starH * 6.28));

    col = col / (1.0 + col * 0.5);
    gl_FragColor = vec4(col, 1.0);
}
