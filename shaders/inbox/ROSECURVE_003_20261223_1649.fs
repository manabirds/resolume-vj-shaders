/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Rose Curve Lotus Mandala", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uPetals", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.28318530718;
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

    float r = length(uv);
    float theta = atan(uv.y, uv.x);

    vec3 col = vec3(0.0);
    int maxLayers = int(uLayers + 0.5);

    for (int i = 0; i < 5; i++) {
        if (float(i) >= float(maxLayers)) continue;
        float fi = float(i);
        float dir = (mod(fi, 2.0) == 0.0) ? 1.0 : -1.0;
        float layerRot = t * dir * 0.5 + fi * 0.785;
        
        float currentTheta = theta + layerRot;
        float radiusTarget = 0.45 + fi * 0.1 + audioBoost * 0.1;
        float rose = radiusTarget * abs(cos(uPetals * currentTheta));
        
        float dist = abs(r - rose);
        float intensity = uGlow / (dist * dist + 1e-4);
        
        vec3 layerColor = vec3(0.0);
        if (i == 0) layerColor = vec3(0.0, 0.9, 1.0);
        else if (i == 1) layerColor = vec3(1.0, 0.1, 0.8);
        else if (i == 2) layerColor = vec3(1.0, 0.8, 0.2);
        else layerColor = vec3(1.0, 1.0, 1.0);
        
        col += layerColor * intensity * (0.5 + 0.5 * audioBoost);
    }

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }

    gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
