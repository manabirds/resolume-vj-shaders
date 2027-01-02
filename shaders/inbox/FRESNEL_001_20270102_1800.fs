/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stepped concentric Fresnel optical lighthouse lens rings refract light through sharp sawtooth annular prism bands.", "INPUTS": [ { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uRingDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSweepSpeed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.5 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSweepSpeed, 8.0);
    float mask = step(uCenterGap, r);
    float rings = fract(r * uRingDensity - t);
    float prism = smoothstep(0.0, 0.2, rings) * smoothstep(0.4, 0.2, rings);
    float beam = max(0.0, cos(theta - t * 1.5));
    vec3 col = vec3(0.1, 0.6, 1.0) * prism * beam + vec3(0.9, 0.3, 0.8) * prism * audioBass * uDispersion;
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) * smoothstep(uCenterGap - 0.02, uCenterGap + 0.02, r);
    gl_FragColor = vec4(col * smoothstep(0.02, 0.08, luma), alpha);
}
