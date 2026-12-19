/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dual-Arc Truchet Tiles with Flowing LED Pulses",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 },
    { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash12(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453123);
}

vec3 getLayer(vec2 uv, float scale, float t, float bass) {
    vec2 st = uv * scale;
    vec2 id = floor(st);
    vec2 gv = fract(st);
    float rnd = hash12(id);
    if (rnd > 0.5) gv.x = 1.0 - gv.x;

    float d1 = length(gv);
    float d2 = length(gv - 1.0);
    float d = min(abs(d1 - 0.5), abs(d2 - 0.5));
    
    float angle = (d1 < d2) ? atan(gv.y, gv.x) : atan(gv.y - 1.0, gv.x - 1.0);
    float pulse = sin(angle * 4.0 + (rnd > 0.5 ? t : -t) * 6.28318) * 0.5 + 0.5;
    pulse = pow(pulse, 4.0);
    
    float line = smoothstep(uLineWidth, 0.0, d);
    float glow = (0.015 / (d + 0.02)) * (0.8 + 1.2 * pulse);
    
    vec3 baseCol = vec3(0.1, 0.8, 1.0) + vec3(0.7, 0.1, 0.5) * sin(rnd * 6.28318 + hueShift * 6.28318);
    return baseCol * (line + glow) * (1.0 + bass * 1.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0;
    float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

    vec3 col = getLayer(uv, uScale, t, bass);
    if (uMultiScale > 0.01) {
        col += getLayer(uv + vec2(0.35, 0.25), uScale * 2.0, t * 1.5, bass) * uMultiScale;
    }

    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
