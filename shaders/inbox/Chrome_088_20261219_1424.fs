/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.8, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "uGloss", "TYPE": "float", "DEFAULT": 28.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash(vec2 p) {
    return fract(sin(dot(p, vec2(17.83, 37.19))) * 43758.5453);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), u.x),
               mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
}

float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    for (int i = 0; i < 4; i++) {
        v += a * noise(p);
        p = p * 2.02 + vec2(1.3, 2.7);
        a *= 0.5;
    }
    return v;
}

float heightField(vec2 p, vec2 tCirc) {
    vec2 warp1 = vec2(fbm(p + tCirc), fbm(p + vec2(5.2, 1.3) - tCirc));
    vec2 warp2 = vec2(fbm(p + 2.0 * warp1 + tCirc.yx), fbm(p + 2.0 * warp1 - tCirc));
    return fbm(p * 1.2 + 1.8 * warp2);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    vec2 tCirc = vec2(cos(loopT), sin(loopT)) * 0.7;
    float aud = pow(clamp(uAudioBass, 0.0, 1.0), 2.5) * 0.4;

    vec2 p = uv * uScale;
    float eps = 0.01;
    float h = heightField(p, tCirc);
    float hx = heightField(p + vec2(eps, 0.0), tCirc);
    float hy = heightField(p + vec2(0.0, eps), tCirc);
    vec3 N = normalize(vec3((h - hx) / eps * (1.2 + aud), (h - hy) / eps * (1.2 + aud), 0.8));

    vec3 V = vec3(0.0, 0.0, 1.0);
    vec3 L = normalize(vec3(cos(loopT), sin(loopT), 1.2));
    vec3 R = reflect(-V, N);

    float diff = max(dot(N, L), 0.0);
    float spec = pow(max(dot(R, L), 0.0), uGloss);
    float fresnel = pow(1.0 - max(dot(N, V), 0.0), 3.0);

    vec3 env = 0.5 + 0.5 * cos(R.xyy * 3.14159 + vec3(0.0, 2.0, 4.0));
    vec3 rainbow = 0.5 + 0.5 * cos(6.2831853 * (h * 2.0 + vec3(0.0, 0.33, 0.67)));

    vec3 col = vec3(0.05);
    col += env * 0.6 * diff;
    col += mix(vec3(spec), rainbow * spec, uIridescence);
    col += fresnel * mix(vec3(0.8, 0.9, 1.0), rainbow, 0.5);

    gl_FragColor = vec4(col, 1.0);
}
