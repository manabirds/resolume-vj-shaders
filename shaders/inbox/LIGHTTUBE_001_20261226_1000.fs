/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Rows of vertical architectural LED light tubes flank a clean central pitch-black logo gap while silky symmetrical light glissandos glide outward across the facade. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uTubeCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 }, { "NAME": "uSegLen", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.2, "MAX": 0.7 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float ax = abs(uv.x);
    float centerMask = smoothstep(uCenterGap - 0.05, uCenterGap + 0.05, ax);
    
    float gridX = uv.x * uTubeCount;
    float cellX = fract(gridX) - 0.5;
    float tubeId = floor(gridX);
    
    float tubeSdf = abs(cellX) - 0.08;
    float tubeEdge = smoothstep(0.03, 0.005, tubeSdf);
    
    float bassBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float dir = sign(uDirection) == 0.0 ? 1.0 : sign(uDirection);
    float travel = uv.y * uSegLen - TIME * uSpeed * 2.0 * dir + phase * 6.2831853 * dir;
    float seg = sin(travel * 3.14159265 + tubeId * 0.7) * 0.5 + 0.5;
    seg = pow(seg, 3.0) * (1.0 + 2.0 * bassBoost);
    
    vec3 col = vec3(0.1, 0.7, 0.95) * tubeEdge * seg * uGlow;
    col += vec3(0.9, 0.95, 1.0) * tubeEdge * pow(seg, 5.0);
    
    col *= centerMask;
    
    float l = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, l);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
