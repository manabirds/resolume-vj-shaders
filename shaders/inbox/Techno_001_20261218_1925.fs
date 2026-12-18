/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "uGateOpen", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uLaserIntensity", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float box(vec2 p, vec2 b) {
    vec2 d = abs(p) - b;
    return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= uScale;
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bass = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
    
    float slide = (sin(t) * 0.5 + 0.5) * uGateOpen + bass * 0.08;
    vec2 gateUVLeft = uv + vec2(slide + 0.35, 0.0);
    vec2 gateUVRight = uv - vec2(slide + 0.35, 0.0);
    
    float dLeft = box(gateUVLeft, vec2(0.3, 0.65));
    float dRight = box(gateUVRight, vec2(0.3, 0.65));
    float gateDist = min(dLeft, dRight);
    
    vec2 trussP = abs(uv);
    float truss = abs(trussP.x + trussP.y - 0.5) - 0.015;
    float dTruss = smoothstep(0.008, 0.0, truss);
    
    vec3 lightPos = vec3(sin(t * 2.0) * 0.5, cos(t * 2.0) * 0.5, 0.5);
    vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
    vec3 norm = normalize(vec3(uv * 1.5, 0.5));
    float diff = max(dot(norm, lightDir), 0.1);
    float spec = pow(max(dot(reflect(-lightDir, norm), vec3(0.0, 0.0, 1.0)), 0.0), 16.0);
    
    vec3 metalCol = vec3(0.2, 0.22, 0.25) * diff + vec3(0.8) * spec * 0.7;
    float gateMask = smoothstep(0.01, 0.0, gateDist);
    vec3 col = metalCol * gateMask + vec3(0.15, 0.17, 0.2) * dTruss;
    
    float laserY = sin(t * 4.0) * 0.45;
    float laser = smoothstep(0.008, 0.0, abs(uv.y - laserY)) * uLaserIntensity;
    vec3 laserCol = vec3(1.0, 0.05, 0.2) * laser * (1.0 + bass * 2.0);
    
    float centerGap = smoothstep(0.02, 0.0, abs(uv.x) - slide * 0.2);
    laserCol += vec3(0.0, 0.8, 1.0) * centerGap * 0.5;
    col += laserCol;
    
    col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
