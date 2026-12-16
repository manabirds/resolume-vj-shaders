/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Black Hole Accretion Disk & Corona Flare Layer 3 Overlay",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 },
    { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uCorona", "TYPE": "float", "DEFAULT": 7.5, "MIN": 2.0, "MAX": 20.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
vec3 hueRotate(vec3 col, float angle) {
    vec3 k = vec3(0.57735, 0.57735, 0.57735);
    float cosAngle = cos(angle * 6.2831853);
    return col * cosAngle + cross(k, col) * sin(angle * 6.2831853) + k * dot(k, col) * (1.0 - cosAngle);
}

float hash21(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    float a = hash21(i);
    float b = hash21(i + vec2(1.0, 0.0));
    float c = hash21(i + vec2(0.0, 1.0));
    float d = hash21(i + vec2(1.0, 1.0));
    return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    for(int i = 0; i < 4; i++) {
        v += a * noise(p);
        p *= 2.02;
        a *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);

    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tCirc = vec2(cos(t), sin(t));

    float swirlAngle = theta + uSwirl / max(r, 0.05) - tCirc.x * 2.0;
    vec2 polarP = vec2(r * 4.0, swirlAngle * 1.5 + tCirc.y * 1.5);
    float diskNoise = fbm(polarP + vec2(tCirc.x * 0.5, tCirc.y * 0.5));

    float flareKick = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5) * 0.6;
    float coronaFalloff = exp(-abs(r - uRadius) * (uCorona - flareKick * 3.0));

    float diskInt = coronaFalloff * (0.6 + 0.8 * diskNoise);
    diskInt += exp(-r * (uCorona * 1.4)) * 0.5;

    float eventHorizon = smoothstep(uRadius * (1.0 - flareKick * 0.15), uRadius + 0.02, r);
    diskInt *= eventHorizon;

    vec3 colCyan = vec3(0.0, 0.9, 1.0);
    vec3 colGold = vec3(1.0, 0.65, 0.1);
    vec3 colCore = vec3(1.0, 1.0, 1.0);

    vec3 col = mix(colGold, colCyan, smoothstep(uRadius, uRadius + 0.35, r));
    col += colCore * pow(diskInt, 3.5) * 1.5;
    col *= diskInt * 2.0;
    col = hueRotate(col, uHueShift);

    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
