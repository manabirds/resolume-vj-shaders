/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetrical magnetic dipole field lines radiate in smooth curved arcs between twin charged poles.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uPoleDist", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.2, "MAX": 1.2 }, { "NAME": "uFieldDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 }, { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p1 = vec2(-uPoleDist * 0.5, 0.0);
    vec2 p2 = vec2(uPoleDist * 0.5, 0.0);
    vec2 d1 = uv - p1;
    vec2 d2 = uv - p2;
    float r1 = length(d1), r2 = length(d2);
    float psi = (d1.y / max(r1*r1, 1e-4)) - (d2.y / max(r2*r2, 1e-4));
    float fieldVal = abs(sin(psi * uFieldDensity + mod(TIME * uSpeed * uPulseRate, 6.2831853)));
    float pulse = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float line = smoothstep(0.15, 0.0, fieldVal) * (1.0 / (r1 * r2 + 0.2));
    vec3 col = vec3(0.0, 0.7, 1.0) * line * uGlow + vec3(0.8, 0.2, 0.9) * pulse * 0.5;
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col * smoothstep(0.02, 0.08, luma), alpha);
}
