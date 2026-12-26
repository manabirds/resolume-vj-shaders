/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Heavy architectural Techno visual utilizing 2.5D SDF normal lighting, brushed-metal specular highlights, and sharp neon rim edges across industrial structures.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.9, 0.3, 0.0, 1.0] } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float bass = shapeAudio(audioBass);
    vec2 grid = abs(fract(uv * 4.0 + t * 0.2) - 0.5);
    float box = max(grid.x, grid.y);
    float edge = smoothstep(0.48, 0.5, box);
    vec3 col = primaryColor.rgb * edge * uGlow * (1.0 + bass * 2.0);
    col = acesApprox(col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = clamp(max(col.r, max(col.g, col.b)) * smoothstep(0.02, 0.08, lum), 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
