/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] High-speed 3D perspective neon tunnel for EDM festivals.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float tLoop = mod(TIME * uSpeed, 8.0) / 8.0;
    float z = mod(tLoop * 4.0, 1.0);
    vec2 p = uv / (z + 0.1);
    float d = max(abs(p.x), abs(p.y));
    float ring = abs(sin(d * 10.0 - tLoop * 6.2831853));
    float fw = max(fwidth(ring), 1e-4);
    float mask = smoothstep(0.1, 0.0, ring / fw) * smoothstep(1.5, 0.2, d);
    float audioLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    vec3 baseCol = 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + uHueShift * 6.2831853);
    vec3 col = baseCol * mask * uGlow * (1.0 + audioLow * 2.0);
    col = (1.0 - exp(-col * 1.3));
    float luma = max(col.r, max(col.g, col.b));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
