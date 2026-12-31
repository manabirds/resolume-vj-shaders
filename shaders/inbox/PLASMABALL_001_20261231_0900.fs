/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Volatile jagged electric arcs crackle radially outward from a bright inner core to terminate against a delicate spherical glass rim floating isolated in deep black space.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uArcCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 }, { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.3, "MAX": 1.2 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hash(float n) { return fract(sin(n) * 43758.5453123); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    float audioHighShaped = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    float arcs = 0.0;
    for (int i = 0; i < 10; i++) {
        if (float(i) >= uArcCount) continue;
        float fi = float(i);
        float id = fi * 1.570796;
        float angleOffset = id + sin(t + fi) * uTurbulence;
        float dAngle = abs(mod(theta - angleOffset + 3.14159265, 6.2831853) - 3.14159265);
        
        float bolt = smoothstep(0.08 + audioHighShaped * 0.05, 0.0, dAngle) * smoothstep(uRadius, 0.0, abs(r - 0.5 * uRadius));
        arcs += bolt * (0.5 + 0.5 * sin(r * 20.0 - t * 5.0 + hash(fi)));
    }
    
    float core = smoothstep(0.2, 0.0, r);
    float rim = smoothstep(0.01, 0.0, abs(r - uRadius));
    
    vec3 col = vec3(0.0, 0.7, 1.0) * arcs +
               vec3(0.6, 0.2, 1.0) * core * 2.0 +
               vec3(1.0, 1.0, 1.0) * rim;
               
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    alpha *= smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}
