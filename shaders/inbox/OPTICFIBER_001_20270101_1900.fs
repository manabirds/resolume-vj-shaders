/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Glowing optical fiber strands shoot outward from a protected dark circular zone in the canvas center.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.7 }, { "NAME": "uFiberCount", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 64.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float low = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float strands = sin(theta * uFiberCount + t * 2.0);
    strands = pow(clamp(strands, 0.0, 1.0), 12.0);
    
    float mask = smoothstep(uCenterGap, uCenterGap + 0.1, r);
    float pulse = sin(r * 12.0 - t * 4.0 + low * 4.0) * 0.5 + 0.5;
    
    float intensity = strands * mask * (pulse + 0.5) * uGlow / (r + 0.1);
    vec3 col = vec3(0.0, 0.8, 1.0) * intensity;
    col += vec3(0.0, 1.0, 0.6) * intensity * pulse;
    
    col = acesApprox(col);
    float luma = dot(col, vec2(0.299, 0.587));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
