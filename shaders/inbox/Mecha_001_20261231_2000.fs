/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Counter-rotating armored turbine rings and precision-cut mechanical gears interlock around a blazing central energy core.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uGears", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.3, "MAX": 0.6 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec3 col = vec3(0.0);
    if (r > uCenterGap && r < 0.75) {
        float gear = cos(theta * uGears + t * 4.0);
        float ring = smoothstep(0.05, 0.01, abs(r - 0.55 + gear * 0.04));
        col = vec3(0.1, 0.6, 1.0) * ring * uGlow;
    } else if (r <= uCenterGap) {
        float core = smoothstep(uCenterGap, 0.0, r);
        col = vec3(0.8, 0.2, 1.0) * core * uGlow;
    }
    col = acesApprox(col);
    float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
