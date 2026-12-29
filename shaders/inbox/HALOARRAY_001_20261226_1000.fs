/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uTiltAmp", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uSegCount", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 32.0 }, { "NAME": "uChaseSpeed", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.0, "MAX": 6.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ], "DESCRIPTION": "A vertical stack of motorized circular LED rings tilts in counter-phase choreography while segmented DMX pulse chases race around their beveled perimeters against pure black. [Layer3 / Blend: Add or Screen]" }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec3 col = vec3(0.0);
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    const int NUM_RINGS = 7;
    for (int i = 0; i < NUM_RINGS; i++) {
        float fi = float(i) - 3.0;
        float yOffset = fi * 0.12 * uScale;
        float tilt = sin(t + fi * 0.5) * uTiltAmp;
        
        vec2 p = uv - vec2(0.0, yOffset);
        p.y /= (1.0 + tilt);
        
        float r = length(p);
        float radius = 0.35 * uScale;
        float ringDist = abs(r - radius);
        
        float theta = atan(p.y, p.x);
        float segId = floor((theta + 3.14159) / 6.2831853 * uSegCount);
        float segHash = fract(sin(segId * 12.9898) * 43758.5453);
        
        float chase = step(0.5, sin(segId + t * uChaseSpeed + segHash * 6.2831853));
        float intensity = (chase + 0.2) * (1.0 + audioKick);
        
        float ring = 0.003 / (ringDist + 0.001) * intensity * uGlow;
        ring *= smoothstep(0.4, 0.05, abs(fi));
        
        vec3 ringCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.9, 0.2, 1.0), float(i) / 6.0);
        col += ringCol * ring;
    }
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
