/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Tall vertically striated aurora curtains billow across a vast polar dome as slow solar-wind waves ripple smoothly through overlapping luminous atmospheric folds.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 }, { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 cosinePalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) { return a + b * cos(6.2831853 * (c * t + d)); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    float audioM = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.0);
    for(int i = 1; i <= 4; i++) {
        float fi = float(i);
        float yOffset = uv.y - (uHeight + 0.1 * fi + 0.05 * tCircle.x);
        float xStretch = uv.x * (uScale + fi * 0.5) + tCircle.y * 0.4;
        float noiseVal = sin(xStretch * 3.14159265 + fi * 1.5 + tCircle.x * 2.0);
        float curtain = exp(-max(0.0, yOffset - noiseVal * 0.15) * (6.0 + fi * 2.0));
        float verticalStreak = smoothstep(-0.5, 0.5, uv.y) * (0.8 + 0.5 * sin(uv.x * 12.0 + fi + tCircle.y));
        float intensity = curtain * verticalStreak * (uIntensity + audioM * 1.5);
        vec3 layerCol = cosinePalette(uv.x * 0.2 + fi * 0.15 + t * 0.1, vec3(0.5,0.5,0.5), vec3(0.5,0.5,0.5), vec3(1.0,1.0,1.0), vec3(0.0,0.33,0.67));
        col += layerCol * intensity;
    }
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
