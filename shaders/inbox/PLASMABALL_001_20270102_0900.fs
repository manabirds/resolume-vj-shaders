/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Jagged electric tendrils whip outward from a hidden suspended core and snap onto drifting magnetic contact points around a razor-thin translucent sphere silhouette.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uArcCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 }, { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.3, "MAX": 1.2 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
const float TWO_PI = 6.2831853;

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioSnap = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    if (r < uRadius) {
        float rim = smoothstep(uRadius - 0.02, uRadius, r) * (1.0 - smoothstep(uRadius, uRadius + 0.02, r));
        col += vec3(0.0, 0.8, 1.0) * rim * 0.8;
        
        for (int i = 0; i < 10; i++) {
            float fi = float(i);
            if (fi < uArcCount) {
                float arcAngle = fi * (TWO_PI / uArcCount) + sin(t + fi) * uTurbulence;
                float dTheta = abs(mod(theta - arcAngle + PI, TWO_PI) - PI);
                float arc = smoothstep(0.08, 0.0, dTheta * r) * (1.0 - r / uRadius);
                col += vec3(0.6, 0.1, 1.0) * arc * (1.0 + audioSnap * 3.0);
            }
        }
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
