/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 },
    { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uCorona", "TYPE": "float", "DEFAULT": 7.5, "MIN": 2.0, "MAX": 20.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash(vec2 p) { return fract(sin(dot(p, vec2(12.7, 311.1))) * 43758.5453); }

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), u.x),
               mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);

    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

    float swirlAngle = theta + uSwirl / max(r, 0.05) - t * 2.0;
    vec2 polarP = vec2(swirlAngle * 1.5, r * 8.0);
    float n = noise(polarP + vec2(cos(t), sin(t)));

    float horizon = smoothstep(uRadius, uRadius + 0.015, r);
    float coronaFalloff = exp(-abs(r - uRadius) * uCorona);

    float disk = coronaFalloff * (0.8 + 0.6 * n) * horizon;
    disk *= (1.0 + audio * 1.8);

    vec3 colDisk = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.75, 0.2), smoothstep(uRadius, uRadius + 0.15, r));
    vec3 col = colDisk * disk;
    col += vec3(1.0, 1.0, 1.0) * exp(-abs(r - uRadius) * (uCorona * 3.0)) * horizon * 1.5;

    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
