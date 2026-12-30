/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Multiple acoustic point sources interfere across space to form intricate standing wave patterns, quantizing into glowing diamond nodes that oscillate between complementary states.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 24.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uCellCollapse", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    vec2 p = uv * uScale;
    float waveSum = 0.0;
    for (int i = 0; i < 5; i++) {
        float fi = float(i) * 1.256;
        vec2 center = vec2(sin(t + fi), cos(t * 0.7 + fi)) * 2.5;
        float d = length(p - center);
        waveSum += sin(d * 3.0 - t * 2.0) / (d + 0.5);
    }
    float sqVal = waveSum * waveSum;
    vec2 grid = abs(fract(p - 0.5) - 0.5) / fwidth(p);
    float lattice = min(grid.x, grid.y);
    float latticeMask = smoothstep(0.1, 0.0, lattice);
    vec3 col = vec3(0.0, 0.7, 1.0) * sqVal * latticeMask * uGlow;
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
