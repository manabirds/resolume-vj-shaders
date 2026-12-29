/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Diamond geometric wireframe overlay with logo protection zone.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uAspectSkew", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uFlareGain", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.5, 8.0) * 0.785398;
    vec2 tCircle = vec2(cos(t), sin(t));

    float d1 = abs(uv.x) + abs(uv.y) * uAspectSkew;
    float audioP = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float distFromCenter = length(uv);
    
    float pat = fract(d1 * uScale - TIME * uSpeed * uDirection + tCircle.x * 0.2);
    float line = smoothstep(0.04, 0.0, abs(pat - 0.5) - 0.1);
    
    float cornerFlare = pow(max(0.0, 1.0 - distFromCenter * 1.5), 3.0) * uFlareGain * (1.0 + audioP * 2.0);
    
    vec3 col = vec3(0.0);
    vec3 cyan = vec3(0.0, 0.9, 1.0);
    vec3 magenta = vec3(1.0, 0.1, 0.8);
    vec3 ice = vec3(0.8, 0.95, 1.0);
    
    col += cyan * line * uGlog;
    col += magenta * cornerFlare;
    col += ice * smoothstep(uCenterGap - 0.05, uCenterGap, distFromCenter) * 0.2;
    
    // Logo Safe Zone Mask
    float safeMask = smoothstep(uCenterGap - 0.02, uCenterGap + 0.05, distFromCenter);
    col *= safeMask;
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
