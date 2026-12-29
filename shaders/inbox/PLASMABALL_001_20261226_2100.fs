/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Brilliant purple and magenta lightning tendrils shoot outward from a central electrode core, branching and fading against the edges of a dark spherical containment zone.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uArcCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 }, { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.3, "MAX": 1.2 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float loopProgress = mod(TIME * uSpeed * 0.1, 1.0);
    float t = loopProgress * 6.2831853;
    float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    float arcSum = 0.0;
    
    for (int i = 0; i < 10; i++) {
        if (float(i) < uArcCount) {
            float id = float(i);
            float baseAngle = id * (6.2831853 / uArcCount);
            float turb = sin(theta * (3.0 + id) + t * (2.0 + id * 0.5)) * uTurbulence * (1.0 + audioBoost * 1.5);
            float angleDiff = abs(mod(theta - baseAngle + turb + 3.14159265, 6.2831853) - 3.14159265);
            float distToArc = angleDiff * r;
            float intensity = 0.015 / (distToArc + 0.005);
            arcSum += intensity * smoothstep(uRadius, uRadius * 0.1, r);
        }
    }
    
    vec3 cyan = vec3(0.0, 0.9, 1.0);
    vec3 violet = vec3(0.6, 0.1, 0.9);
    vec3 white = vec3(1.0, 1.0, 1.0);
    
    col += cyan * arcSum * 0.5;
    col += violet * arcSum * 0.4;
    col += white * pow(arcSum, 2.0) * 0.3;
    
    float sphereMask = smoothstep(uRadius, uRadius - 0.05, r);
    col *= sphereMask;
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
