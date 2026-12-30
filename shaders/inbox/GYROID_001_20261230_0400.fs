/*{ "ISFVSN": "2.0", "DESCRIPTION": "A porous triply-periodic gyroid lattice structure glows with bright rim illumination against black. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 1.0, "MAX": 4.5 }, { "NAME": "uThickness", "TYPE": "float", "DEFAULT": 0.12, "MIN": 0.04, "MAX": 0.32 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.65 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
float gyroidSdf(vec3 p, float scale, float thickness) {
    vec3 q = p * scale;
    return abs(dot(sin(q), cos(q.zxy))) / scale - thickness;
}
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    if (length(uv) < uCenterGap) { gl_FragColor = vec4(0.0); return; }
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    vec3 ro = vec3(0.0, 0.0, -3.5);
    vec3 rd = normalize(vec3(uv, 1.2));
    float d = 0.0;
    float minDst = 100.0;
    for(int i=0; i<48; i++) {
        vec3 p = ro + rd * d;
        float currentScale = uScale + 0.1 * sin(t);
        float dist = gyroidSdf(p, currentScale, uThickness);
        minDst = min(minDst, abs(dist));
        if(abs(dist) < 0.002 || d > 6.0) break;
        d += max(abs(dist), 0.02);
    }
    vec3 col = vec3(0.2, 0.7, 1.0) * (uGlow / (minDst * 30.0 + 0.1));
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
