/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An intricate symmetrical sacred-geometry star polygon wireframe lattice frames a clean center logo zone with interlocking luminous strings.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.7 }, { "NAME": "uVertices", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec3 col = vec3(0.0);
    if (r > uCenterGap) {
        float angStep = 6.2831853 / uVertices;
        float a = mod(theta + t, angStep) - angStep * 0.5;
        float d = abs(a) * r;
        float line = smoothstep(0.02, 0.005, d);
        float ring = smoothstep(0.02, 0.005, abs(r - 0.6));
        col = (vec3(0.0, 0.8, 1.0) * line + vec3(0.9, 0.2, 0.9) * ring) * uGlow;
    }
    col = acesApprox(col);
    float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
