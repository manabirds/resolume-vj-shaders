/*{ "ISFVSN": "2.0", "TYPE": "RENDER", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Vivid circular polariscope isochromatic stress rings compress rhythmically around the outer viewport border, radiating optical birefringence while keeping the entire central zone strictly dark and transparent.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uFringeFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 36.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.46, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float r = length(uv);
    float stress = sin(r * uFringeFreq - t * 2.0);
    vec3 col = 0.5 + 0.5 * cos(6.2831853 * (stress * vec3(1.0, 1.15, 1.32) + vec3(0.0, 0.33, 0.67)));
    col *= uGlow * smoothstep(0.2, 0.5, r);
    if (r < uCenterGap) { col = vec3(0.0); }
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col * smoothstep(0.02, 0.08, luma), alpha);
}
