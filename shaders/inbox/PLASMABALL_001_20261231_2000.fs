/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A radial plasma ball generates jagged electric arcs shooting outward from a central electrode core against a pitch-black background.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uArcCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 }, { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.3, "MAX": 1.2 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    float audioMod = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    if (r > uRadius) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    vec3 col = vec3(0.0);
    for (int i = 0; i < 10; i++) {
        if (float(i) < uArcCount) {
            float targetAngle = float(i) * (6.2831853 / uArcCount);
            float wave = sin(theta * 3.0 + t * 3.0 + float(i)) * 0.2 * uTurbulence;
            float dist = abs(theta - (targetAngle + wave));
            
            float arc = 0.005 / (dist * r + 0.005) * smoothstep(uRadius, 0.0, r);
            arc *= (1.0 + audioMod * 2.0);
            
            col += vec3(0.0, 0.85, 1.0) * arc;
            col += vec3(0.6, 0.1, 1.0) * arc * 0.6;
        }
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
