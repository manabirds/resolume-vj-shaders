/*{ "ISFVSN": "2.0", "TYPE": "ISFSOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Vibrant pop festival visual with glossy hearts, stars, and bokeh bubbles.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.01, "MAX": 0.08 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
#define PI 3.14159265359

float sdHeart(vec2 p) {
    p.y -= 0.1;
    p.x = abs(p.x);
    if (p.y + p.x > 1.0)
        return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(0.125);
    return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - vec2(0.5, 0.5), p - vec2(0.5, 0.5)))) * sign(p.x - p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    
    uv *= uScale;
    float audioM = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    // Floating bouncy heart
    vec2 pHeart = uv - vec2(0.0, 0.1 * sin(t * 2.0));
    pHeart *= (1.0 + 0.2 * audioM);
    float hDist = sdHeart(pHeart * 2.5);
    float heartShape = smoothstep(0.05, 0.0, hDist);
    
    // Sparkle bubbles
    float sparkle = 0.0;
    for (int i = 0; i < 5; i++) {
        float fi = float(i);
        vec2 pos = vec2(sin(t + fi * 1.5) * 0.6, cos(t * 0.8 + fi * 2.0) * 0.5);
        float d = length(uv - pos);
        sparkle += uGlow / (d + 0.01);
    }
    
    vec3 col = vec3(1.0, 0.2, 0.6) * heartShape + vec3(1.0, 0.9, 0.2) * sparkle * 0.3;
    col += vec3(0.1, 0.8, 1.0) * (1.0 - length(uv) * 0.8);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
