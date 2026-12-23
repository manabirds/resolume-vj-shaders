/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Precision geometric optical iris shutter", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.01, "MIN": 0.002, "MAX": 0.03 }, { "NAME": "uBlades", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }, { "NAME": "uOpenAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.35, "MAX": 0.9 }, { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 48.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

    float openAmt = max(uOpenAmount + audioKick * 0.1, 0.35);
    float sector = 6.2831853 / uBlades;
    float localTheta = mod(theta + t, sector) - sector * 0.5;
    
    float bladeEdge = abs(localTheta) - openAmt;
    float bladeGlow = uGlow / (abs(bladeEdge) + uGlow);
    
    float ticks = abs(sin(theta * uTickDensity));
    float ring = smoothstep(0.45, 0.46, r) * smoothstep(0.48, 0.47, r) * ticks;

    vec3 col = vec3(0.0, 0.8, 1.0) * bladeGlow + vec3(1.0) * ring;
    col *= smoothstep(0.3, 0.35, r);

    col = col / (col + vec3(1.0));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
