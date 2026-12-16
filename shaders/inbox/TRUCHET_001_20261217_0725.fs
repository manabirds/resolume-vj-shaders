/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glowing Truchet Tile Dual-Arc Circuit Layer 3 Overlay",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 },
    { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash21(vec2 p) {
    p = fract(p * vec2(234.34, 435.345));
    p += dot(p, p + 34.23);
    return fract(p.x * p.y);
}

vec3 hueRotate(vec3 col, float a) {
    vec3 k = vec3(0.57735);
    float c = cos(a * 6.2831853);
    return col * c + cross(k, col) * sin(a * 6.2831853) + k * dot(k, col) * (1.0 - c);
}

vec3 drawTruchet(vec2 uv, float scale, float t, float bassKick) {
    vec2 st = uv * scale;
    vec2 id = floor(st);
    vec2 gv = fract(st);

    float h = hash21(id);
    if(h > 0.5) gv.x = 1.0 - gv.x;

    vec2 c1 = gv - vec2(0.0, 0.0);
    vec2 c2 = gv - vec2(1.0, 1.0);
    float d1 = abs(length(c1) - 0.5);
    float d2 = abs(length(c2) - 0.5);
    
    float d = min(d1, d2);
    vec2 activeC = (d1 < d2) ? c1 : c2;
    float angle = atan(activeC.y, activeC.x);

    float pulse = sin(angle * 4.0 - t * 4.0 + h * 6.28318);
    pulse = pow(clamp(pulse * 0.5 + 0.5, 0.0, 1.0), 3.0) * (1.0 + bassKick * 2.0);

    float glow = (uLineWidth * 0.5) / (d + 0.015);
    vec3 colorCircuit = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.2, 0.6), h);
    return colorCircuit * (glow * (0.8 + pulse * 1.5));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bassKick = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);

    vec3 c1 = drawTruchet(uv, uScale, t, bassKick);
    vec3 c2 = drawTruchet(uv + vec2(1.23, 2.34), uScale * 1.7, -t * 0.8, bassKick);
    vec3 col = mix(c1, c1 + c2, uMultiScale);

    col = hueRotate(col, uHueShift);
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
