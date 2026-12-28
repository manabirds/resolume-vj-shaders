/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Heavy hydraulic titanium gate segments slide inward with razor-sharp anisotropic specular highlights and dark core framing.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    // Prevent center ray obstruction
    if(length(uv) < 0.35) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    vec2 p = uv * uScale;
    float ram = sin(t) * 0.25;
    
    float gateH = step(0.6, abs(p.x) + ram);
    float gateV = step(0.8, abs(p.y));
    float structure = max(gateH, gateV);
    
    vec3 metalCol = vec3(0.7, 0.75, 0.8) * structure;
    float spec = pow(clamp(1.0 - abs(fract(p.x * 2.0) - 0.5) * 4.0, 0.0, 1.0), 16.0);
    
    vec3 col = metalCol + vec3(1.0, 0.2, 0.1) * spec * uIntensity;
    col *= uGlow;
    col = acesApprox(col);
    
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = clamp(lum * 1.5, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
