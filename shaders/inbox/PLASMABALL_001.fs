/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial Plasma Arc Ball with Lightning Discharge",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uArcCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 },
    { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.3, "MAX": 1.2 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define PI 3.14159265359

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash11(float p) {
    p = fract(p * 0.1031);
    p *= p + 33.33;
    p *= p + p;
    return fract(p);
}

float noise(vec2 p) {
    vec2 ip = floor(p);
    vec2 u = fract(p);
    u = u * u * (3.0 - 2.0 * u);
    float res = mix(
        mix(hash11(dot(ip, vec2(1.0, 57.0))), hash11(dot(ip + vec2(1.0, 0.0), vec2(1.0, 57.0))), u.x),
        mix(hash11(dot(ip + vec2(0.0, 1.0), vec2(1.0, 57.0))), hash11(dot(ip + vec2(1.0, 1.0), vec2(1.0, 57.0))), u.x), u.y);
    return res;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    vec2 tCirc = vec2(cos(loopT), sin(loopT));
    float sparkBoost = shapeAudio(uAudioHigh);
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 10; i++) {
        if (float(i) < uArcCount) {
            float baseAngle = float(i) * (6.2831853 / uArcCount);
            float disp = abs(noise(vec2(r * 8.0 - tCirc.x * 2.5, float(i) * 3.7 + tCirc.y * 2.0)) - 0.5) * 2.0;
            disp += abs(noise(vec2(r * 20.0 + tCirc.y * 3.0, float(i) * 8.1 - tCirc.x * 2.0)) - 0.5) * 1.0;
            disp *= uTurbulence * (1.0 + sparkBoost * 1.2) * (r + 0.15);
            
            float arcAngle = baseAngle + (disp - uTurbulence * 0.5) * 0.8;
            float dAng = abs(mod(theta - arcAngle + PI, PI * 2.0) - PI);
            float arcDist = dAng * r;
            
            float beam = 0.002 / (arcDist + 0.0018);
            float glow = 0.012 / (arcDist * arcDist * 8.0 + 0.01);
            
            vec3 arcCol = mix(vec3(0.1, 0.6, 1.0), vec3(0.7, 0.1, 0.95), float(i) / uArcCount);
            col += (arcCol * glow + vec3(0.9, 0.95, 1.0) * beam * 0.5) * (1.0 - smoothstep(uRadius * 0.7, uRadius, r));
        }
    }
    
    float centerCore = 0.02 / (r * r * 15.0 + 0.02);
    col += vec3(0.2, 0.7, 1.0) * centerCore * (1.0 + sparkBoost);
    
    float fade = 1.0 - smoothstep(uRadius * 0.85, uRadius, r);
    col *= fade;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
