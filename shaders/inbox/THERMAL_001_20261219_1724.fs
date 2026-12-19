/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4] Dynamic thermography heat-map and isotherm contours visual",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 ironbow(float t) {
    t = clamp(t, 0.0, 1.0);
    vec3 c0 = vec3(0.02, 0.02, 0.15);
    vec3 c1 = vec3(0.35, 0.0, 0.6);
    vec3 c2 = vec3(0.85, 0.1, 0.3);
    vec3 c3 = vec3(1.0, 0.65, 0.0);
    vec3 c4 = vec3(1.0, 1.0, 0.95);
    if (t < 0.25) return mix(c0, c1, t * 4.0);
    if (t < 0.50) return mix(c1, c2, (t - 0.25) * 4.0);
    if (t < 0.75) return mix(c2, c3, (t - 0.50) * 4.0);
    return mix(c3, c4, (t - 0.75) * 4.0);
}

vec3 rotateHue(vec3 col, float shift) {
    vec3 k = vec3(0.57735);
    float c = cos(shift * 6.2831853);
    float s = sin(shift * 6.2831853);
    return col * c + cross(k, col) * s + k * dot(k, col) * (1.0 - c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioBoost = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);

    vec2 p = uv * uScale;
    float w1 = sin(p.x + cos(loopT) + sin(p.y * 1.5));
    float w2 = cos(p.y + sin(loopT) + cos(p.x * 1.5));
    vec2 warpedP = p + vec2(w1, w2) * 0.45;

    float field = 0.5 + 0.5 * sin(warpedP.x * 2.0 + sin(loopT));
    field = field * 0.6 + 0.4 * (0.5 + 0.5 * cos(warpedP.y * 2.5 + cos(loopT)));
    field += uHeatBias + audioBoost * 0.35;
    field = clamp(field, 0.0, 1.0);

    float contour = abs(fract(field * 12.0) - 0.5) * 2.0;
    contour = smoothstep(0.1, 0.0, contour) * uContourBoost;

    vec3 col = ironbow(field) + vec3(contour * 0.7);
    col = rotateHue(col, hueShift);
    gl_FragColor = vec4(col, 1.0);
}
