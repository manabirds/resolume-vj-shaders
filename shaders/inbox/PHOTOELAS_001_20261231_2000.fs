/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Circular polariscope isochromatic stress fringes bloom across the outer viewport while keeping the center strictly dark and transparent.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uFringeFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 36.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.46, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec3 col = vec3(0.0);
    if (r > uCenterGap) {
        float stress = sin(r * uFringeFreq - t * 2.0 + sin(theta * 4.0) * 0.5);
        stress = abs(stress);
        stress = pow(stress, 2.0);
        vec3 fringeCol = 0.5 + 0.5 * cos(6.2831853 * (stress * vec3(1.0, 1.15, 1.32) + vec3(0.0, 0.33, 0.67)));
        float mask = smoothstep(uCenterGap, uCenterGap + 0.1, r);
        col = fringeCol * stress * uGlow * mask;
    }
    col = acesApprox(col);
    float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
