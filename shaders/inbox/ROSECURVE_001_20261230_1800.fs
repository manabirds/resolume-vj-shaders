/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A glowing polar rose-curve lotus mandala blooms outward with intricate multi-layered petal symmetry against stark blackness.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uPetals", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    for(int i = 0; i < 5; i++) {
        if (float(i) >= uLayers) continue;
        float fi = float(i);
        float radius = 0.35 + fi * 0.12 + audio * 0.08;
        float rot = t * (mod(fi, 2.0) == 0.0 ? 1.0 : -1.0) * 0.5;
        float petalDist = abs(r - radius * abs(cos(uPetals * (theta + rot))));
        float intensity = uGlow / max(petalDist, 0.001);
        
        vec3 layerColor = vec3(0.0);
        if(i == 0) layerColor = vec3(0.0, 0.8, 1.0);
        else if(i == 1) layerColor = vec3(1.0, 0.1, 0.6);
        else if(i == 2) layerColor = vec3(1.0, 0.8, 0.2);
        else layerColor = vec3(1.0, 1.0, 1.0);
        
        col += layerColor * intensity;
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
