/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Stepped annular prism ridges refract simulated illumination through sharp sawtooth boundaries while shielding a dark central area.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uRingDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSweepSpeed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    if (r < uCenterGap) { gl_FragColor = vec4(0.0); return; }
    float t = mod(TIME * speed, 8.0);
    float ring = fract(r * uRingDensity - t * uSweepSpeed);
    float edge = abs(dFdx(ring)) + abs(dFdy(ring));
    float line = smoothstep(0.0, edge * 2.0, ring) * smoothstep(1.0, 1.0 - edge * 2.0, ring);
    vec3 col = vec3(0.0, 0.8, 1.0) * (1.0 - line);
    col = acesApprox(col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) * smoothstep(0.02, 0.08, lum);
    gl_FragColor = vec4(col, alpha);
}
