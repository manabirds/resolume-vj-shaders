/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Mainstage EDM festival visual featuring symmetrical neon volumetric laser gates and pulsing light-trail ribbons receding into a deep atmospheric night.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uGateSpacing", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.4, 1.0] }, { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed * 0.5, 8.0) / 8.0 * 6.2831853;
    float bass = shapeAudio(audioBass);
    vec3 col = vec3(0.0);
    vec2 p = uv / max(abs(uv.y) + 0.1, 0.1);
    float z = fract(p.y * 1.5 - t * 2.0);
    float gate = abs(abs(uv.x) - (0.6 + bass * 0.2));
    float gateEdge = smoothstep(0.04, 0.01, gate) * smoothstep(0.0, 0.2, abs(uv.y));
    col += mix(primaryColor.rgb, secondaryColor.rgb, z) * gateEdge * uGlow * (1.0 + z * 2.0);
    col = acesApprox(col);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
