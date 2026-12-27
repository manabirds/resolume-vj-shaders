/*{ "ISFVSN": "2.0", "TYPE": "RENDER", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A gleaming parametric torus knot floats cleanly in wide pitch-black negative space, displaying sculpted neon rim gradients as brisk energetic beads sprint continuously around its intertwined loops.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uKnotP", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uKnotQ", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 9.0 }, { "NAME": "uTubeRadius", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.4, "MAX": 1.6 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    uv /= uScale;
    float minDist = 10.0;
    float accumGlow = 0.0;
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    for (int i = 0; i < 40; i++) {
        float phi = float(i) * 0.1570796;
        float pVal = uKnotP * phi;
        float qVal = uKnotQ * phi;
        float r = (0.35 + 0.1 * cos(qVal + t)) * 1.2;
        float x = r * cos(pVal);
        float y = r * sin(pVal);
        float z = 0.2 * sin(qVal - t);
        float cA = cos(t * 0.5), sA = sin(t * 0.5);
        mat2 rot = mat2(cA, -sA, sA, cA);
        vec2 p2d = rot * vec2(x, y);
        float d = length(uv - p2d) - uTubeRadius;
        minDist = min(minDist, d);
        accumGlow += 0.0025 / (abs(d) + 0.01) * (1.0 + 2.0 * audioBoost);
    }
    vec3 col = vec3(0.02, 0.85, 0.95) * exp(-15.0 * max(minDist, 0.0));
    col += vec3(0.3, 0.1, 0.9) * accumGlow * 0.35;
    col += vec3(1.0, 0.95, 0.8) * smoothstep(0.015, 0.0, minDist) * (0.8 + 1.2 * audioBoost);
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col * smoothstep(0.02, 0.08, luma), alpha);
}
