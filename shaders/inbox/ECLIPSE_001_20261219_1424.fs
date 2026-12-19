/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 },
    { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uCorona", "TYPE": "float", "DEFAULT": 7.5, "MIN": 2.0, "MAX": 20.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), u.x),
               mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
}

float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    for (int i = 0; i < 4; i++) {
        v += a * noise(p);
        p *= 2.05;
        a *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);

    float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    vec2 timeCirc = vec2(cos(loopT), sin(loopT));

    float swirlAngle = theta + uSwirl / max(r, 0.05) - loopT;
    vec2 polarP = vec2(swirlAngle * 2.0 / 6.2831853, r * 4.0) + timeCirc * 0.25;
    float diskNoise = fbm(polarP * 2.5);

    float rHole = uRadius * (1.0 + 0.15 * pow(clamp(uAudioLow, 0.0, 1.0), 2.5));
    float holeMask = smoothstep(rHole, rHole + 0.02, r);

    float coronaDist = abs(r - rHole);
    float coronaGlow = exp(-coronaDist * uCorona);
    float filament = pow(diskNoise, 2.0) * coronaGlow * 2.5;

    vec3 colCyan = vec3(0.0, 0.85, 1.0);
    vec3 colGold = vec3(1.0, 0.75, 0.2);
    vec3 colWhite = vec3(1.0, 1.0, 1.0);
    vec3 diskCol = mix(colGold, colCyan, sin(swirlAngle * 3.0 + r * 5.0) * 0.5 + 0.5);
    diskCol = mix(diskCol, colWhite, pow(diskNoise, 3.5));

    vec3 finalCol = diskCol * filament * holeMask;
    float luma = max(finalCol.r, max(finalCol.g, finalCol.b));
    finalCol *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(finalCol, alpha);
}
