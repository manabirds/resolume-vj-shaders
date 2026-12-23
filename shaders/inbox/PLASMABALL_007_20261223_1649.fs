/*{ "ISFVSN": "2.0", "TYPE": "ISFSOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial plasma ball with jagged electric arcs for LED overlay.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uArcCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 }, { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.3, "MAX": 1.2 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
#define PI 3.14159265359

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float audioH = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    for (int i = 0; i < 10; i++) {
        if (float(i) >= uArcCount) break;
        float fi = float(i);
        
        float arcAngle = (fi / uArcCount) * 2.0 * PI + t * 0.2;
        float angleDiff = abs(mod(theta - arcAngle + PI, 2.0 * PI) - PI);
        
        float noise = sin(r * 20.0 - t * 3.0 + fi * 4.0) * cos(theta * 5.0 + t) * uTurbulence;
        float arcDist = angleDiff * r + abs(noise) * 0.1;
        
        float glow = 0.005 / (arcDist + 0.005);
        glow *= smoothstep(uRadius, 0.0, r);
        
        vec3 arcColor = mix(vec3(0.0, 0.9, 1.0), vec3(0.7, 0.1, 1.0), fi / uArcCount);
        col += arcColor * glow * (1.0 + audioH * 2.0);
    }
    
    // Core sphere glow
    float core = 0.01 / (abs(r - 0.05) + 0.01);
    col += vec3(1.0) * core;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    col *= smoothstep(uRadius + 0.1, uRadius - 0.1, r);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
