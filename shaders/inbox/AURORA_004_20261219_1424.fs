/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), u.x),
               mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
}

float anisoFBM(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    for (int i = 0; i < 4; i++) {
        v += a * noise(p);
        p = vec2(p.x * 2.1, p.y * 1.5);
        a *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    vec2 tCirc = vec2(cos(loopT), sin(loopT));
    float aud = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 0.8;

    vec3 totalCol = vec3(0.01, 0.02, 0.04);

    for (int i = 0; i < 4; i++) {
        float fi = float(i);
        float xShift = fi * 1.5 + tCirc.x * 0.4;
        float wave = sin(uv.x * 3.5 + loopT + fi * 1.2) * 0.12;
        wave += cos(uv.x * 7.0 - loopT * 0.8) * 0.05;

        float baseLine = -0.25 + fi * 0.15 + wave * (1.0 + aud * 0.3);
        float h = uv.y - baseLine;

        if (h > 0.0) {
            vec2 noiseCoord = vec2(uv.x * uScale + xShift, h * 0.25 + tCirc.y * 0.2);
            float curtain = anisoFBM(noiseCoord);
            float falloff = exp(-h * (2.8 - fi * 0.3));
            float edge = smoothstep(0.0, 0.05, h);
            float lum = curtain * falloff * edge * (uIntensity + aud);

            vec3 colEmerald = vec3(0.0, 1.0, 0.6);
            vec3 colViolet = vec3(0.5, 0.1, 1.0);
            vec3 colCyan = vec3(0.0, 0.8, 1.0);
            vec3 curtainCol = mix(colEmerald, colViolet, h * 1.5);
            curtainCol = mix(curtainCol, colCyan, curtain);

            totalCol += curtainCol * lum * 0.6;
        }
    }

    gl_FragColor = vec4(totalCol, 1.0);
}
