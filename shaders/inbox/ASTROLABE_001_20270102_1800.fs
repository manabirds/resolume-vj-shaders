/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A celestial astrolabe ring system features pseudo-3D tilt matrices, fine degree ticks, and orbital pulse arcs.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uAudioReact", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uExposure", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.4 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0);
    float ring1 = abs(r - 0.55 - sin(theta * 8.0 + t) * 0.02);
    float ring2 = abs(r - 0.75 - cos(theta * 12.0 - t * 1.5) * 0.015);
    float ticks = abs(fract(theta * 24.0 / 6.2831853 + t) - 0.5);
    float mask = step(uCenterGap, r);
    float val = (smoothstep(0.02, 0.0, ring1) + smoothstep(0.02, 0.0, ring2)) * mask;
    val += step(0.4, ticks) * smoothstep(0.8, 0.5, r) * smoothstep(0.5, 0.8, r) * mask;
    vec3 col = vec3(0.0, 0.8, 1.0) * val * uGlow + vec3(0.6, 0.2, 0.9) * audioBass * uAudioReact;
    col = acesApprox(col * uExposure);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) * smoothstep(uCenterGap - 0.02, uCenterGap + 0.02, r);
    gl_FragColor = vec4(col * smoothstep(0.02, 0.08, luma), alpha);
}
