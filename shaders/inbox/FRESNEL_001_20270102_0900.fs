/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stepped concentric Fresnel lens rings cut with sharp sawtooth prism ridges sparkle under counter-rotating beacon highlights framing an untouched pitch-black central disc.", "INPUTS": [ { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uRingDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSweepSpeed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    float t = mod(TIME * uSweepSpeed, 8.0) * 0.78539816;
    float rings = abs(fract(r * uRingDensity - t) - 0.5);
    float a = atan(uv.y, uv.x);
    float beam = max(0.0, cos(a - t * 2.0));
    float edge = smoothstep(0.1, 0.0, rings) * (beam + 0.2 * audioBass);
    vec3 col = vec3(0.8, 0.9, 1.0) * edge + vec3(0.2, 0.6, 1.0) * (rings * uDispersion);
    col = acesApprox(col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col * smoothstep(0.02, 0.08, lum), alpha);
}
