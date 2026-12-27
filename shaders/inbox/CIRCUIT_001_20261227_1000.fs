/*{ "ISFVSN": "2.0", "TYPE": "RENDER", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetrical 45-degree chamfered PCB bus traces and glowing solder vias hug the outer screen margins, funneling rapid synchronized data pulses toward branching perimeter junctions.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    uv *= uScale;
    vec2 gv = abs(uv);
    float d = min(abs(gv.x - 1.5), abs(gv.y - 1.5));
    float trace = 0.02 / (d + 0.01);
    vec3 col = vec3(0.02, 0.85, 0.75) * trace * uGlow;
    float pulse = step(0.8, sin(uv.x * 4.0 - t * 4.0));
    col += vec3(0.9, 0.1, 0.8) * pulse * trace;
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col * smoothstep(0.02, 0.08, luma), alpha);
}
