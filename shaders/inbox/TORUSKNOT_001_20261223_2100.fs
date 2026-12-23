/*{ "ISFVSN": "2.0", "TYPE": "AUTOMATIC", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 3D parametric torus knot neon tube for LED overlays.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uKnotP", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uKnotQ", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 9.0 }, { "NAME": "uTubeRadius", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.4, "MAX": 1.6 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= uScale;
    
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    float minDist = 10.0;
    
    const int STEPS = 30;
    for(int i = 0; i < STEPS; i++) {
        float phi = float(i) * 6.2831853 / float(STEPS);
        float r = 0.3 * (2.0 + sin(uKnotQ * phi));
        vec3 pos = vec3(r * cos(uKnotP * phi + t), r * sin(uKnotP * phi + t), 0.3 * cos(uKnotQ * phi));
        
        vec2 proj = pos.xy / (1.0 + pos.z * 0.5);
        float d = length(uv - proj);
        minDist = min(minDist, d);
    }
    
    float tube = uTubeRadius / (minDist + 0.002);
    col += vec3(0.0, 0.9, 1.0) * tube * (1.0 + audioBoost * 1.5);
    col += vec3(0.8, 0.1, 1.0) * (uTubeRadius * 2.0 / (minDist + 0.01));
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
