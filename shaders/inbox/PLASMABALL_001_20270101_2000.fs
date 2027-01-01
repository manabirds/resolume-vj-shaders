/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Jagged electrostatic lightning tendrils branch outward from an internal electrode toward the perimeter.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uArcCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 }, { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.3, "MAX": 1.2 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    if(r > uRadius) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    vec3 col = vec3(0.0);
    int count = int(uArcCount + 0.5);
    float audioBoost = 1.0 + shapeAudio(uAudioHigh) * 2.0;
    
    for(int i = 0; i < 10; i++) {
        if(float(i) >= float(count)) break;
        float fi = float(i);
        float baseAngle = fi * 0.628318 + sin(t + fi) * 0.5;
        float noise = sin(theta * 8.0 + t * 4.0 + fi) * 0.1 * uTurbulence;
        
        float d = abs(theta - baseAngle + noise);
        float arc = smoothstep(0.08, 0.0, d) * (r / uRadius);
        
        col += vec3(0.5, 0.2, 1.0) * arc * audioBoost;
        col += vec3(0.8, 0.9, 1.0) * smoothstep(0.03, 0.0, d) * audioBoost;
    }
    
    col = col / (1.0 + col);
    float luma = max(col.r, max(col.g, col.b));
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
