/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uLevels", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash21(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise2d(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i + vec2(0.0, 0.0)), hash21(i + vec2(1.0, 0.0)), u.x),
               mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), u.x), u.y);
}

float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    mat2 rot = mat2(0.8, 0.6, -0.6, 0.8);
    for (int i = 0; i < 5; i++) {
        v += a * noise2d(p);
        p = rot * p * 2.02;
        a *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 loopTime = vec2(cos(t), sin(t));

    float yTilt = uv.y / (1.0 - uv.y * uTilt);
    vec2 p = vec2(uv.x / (1.0 - uv.y * uTilt), yTilt) * uScale;
    p += loopTime * 0.8;

    float h = fbm(p) + 0.3 * sin(length(p) * 2.0 - t * 2.0);
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float lineDist = abs(fract(h * uLevels) - 0.5);
    float lineW = max(fwidth(h * uLevels), 0.0001);
    float lineIso = smoothstep(lineW * 1.5, 0.0, lineDist);

    vec3 colCyan = vec3(0.0, 0.85, 1.0);
    vec3 colGold = vec3(1.0, 0.75, 0.2);
    vec3 col = mix(colCyan, colGold, smoothstep(0.3, 0.8, h));
    col *= lineIso * (1.2 + audioBoost * 2.0);

    float glow = exp(-lineDist * 14.0) * (0.35 + audioBoost * 0.7);
    col += mix(colCyan, colGold, h) * glow;

    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
